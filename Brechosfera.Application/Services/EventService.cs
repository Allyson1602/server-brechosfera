using Brechosfera.Application.Interfaces;
using Brechosfera.Application.Notifications;
using Brechosfera.Application.Responses;
using Brechosfera.Application.Mapper;
using Brechosfera.Domain.Abstractions;
using Brechosfera.Domain.Entities;
using Brechosfera.Domain.Repositories;
using Brechosfera.Application.Requests;
using Brechosfera.Domain.ValueObjects;
using Microsoft.Extensions.Caching.Distributed;
using System.Text.Json;

namespace Brechosfera.Application.Services;

public class EventService : BaseService, IEventService
{
    private readonly IEventRepository _repository;
    private readonly IStoreRepository _storeRepository;
    private readonly ICurrentUser _currentUser;
    private readonly IDistributedCache _cache;

    public EventService(
        IUnitOfWork unitOfWork,
        INotifier notifier,
        ICurrentUser currentUser,
        IEventRepository repository,
        IStoreRepository storeRepository,
        IDistributedCache cache
    ) : base(unitOfWork, notifier) {
        _repository = repository;
        _storeRepository = storeRepository;
        _currentUser = currentUser;
        _cache = cache;
    }

    private string EventStoreIdCacheKey(Guid storeId) => $"events:store:{storeId}";

    public async Task<bool> DeleteEventAsync(Guid id, CancellationToken cancellationToken)
    {
        var eventData = await _repository.GetByIdAsync(id);

        if (eventData is null)
        {
            Notify(
                "EventId",
                "O evento informado não foi encontrado."
            );

            return false;
        }

        var store = await _storeRepository.GetByIdAsync(eventData.ResponsibleStoreId);

        if (store is null)
        {
            Notify(
                "StoreId",
                "A loja não foi encontrada."
            );

            return false;
        }

        if (!store.CheckIsOwnedBy(_currentUser.UserId))
        {
            Notify(
                "EventAccessDenied",
                "Você não tem permissão para excluir o evento dessa loja."
            );

            return false;
        }

        if (eventData.DeletedAt.HasValue)
        {
            Notify(
                "DeleteEvent",
                "O evento já foi deletado."
            );

            return false;
        }

        eventData.MarkAsDeleted();

        var success = await CommitAsync(cancellationToken);

        if (success)
            await _cache.RemoveAsync(
                EventStoreIdCacheKey(store.Id),
                cancellationToken);

        return success;
    }

    public async Task<EventResponse?> UpdateEventAsync(Guid id, UpdateEventRequest request, CancellationToken cancellationToken)
    {
        var eventData = await _repository.GetByIdAsync(id);

        if (eventData is null)
        {
            Notify(
                "EventId",
                "O evento informado não foi encontrado."
            );

            return null;
        }

        var store = await _storeRepository.GetByIdAsync(eventData.ResponsibleStoreId);

        if (store is null)
        {
            Notify(
                "StoreId",
                "A loja não foi encontrada."
            );

            return null;
        }

        if (!store.CheckIsOwnedBy(_currentUser.UserId))
        {
            Notify(
                "EventAccessDenied",
                "Você não tem permissão para editar o evento dessa loja."
            );

            return null;
        }

        var newAddress = new Address(
            request.Address.Cep,
            request.Address.Street,
            request.Address.Neighborhood,
            request.Address.City,
            request.Address.StateCode,
            request.Address.State,
            request.Address.Complement
        );

        eventData.UpdateEvent(
            request.Banner,
            request.Name,
            request.Description,
            request.OrganizerName,
            newAddress,
            request.StartDate,
            request.EndDate
        );

        eventData.MarkAsUpdated();

        var success = await CommitAsync(cancellationToken);

        if (!success)
            return null;

        await _cache.RemoveAsync(
            EventStoreIdCacheKey(store.Id),
            cancellationToken);

        return eventData.ToResponse();
    }

    public async Task<IReadOnlyList<EventResponse>> ListEventAsync(CancellationToken cancellationToken)
    {
        IReadOnlyList<Event> events = await _repository.GetAllAsync(cancellationToken);

        return events.ToResponseList();
    }

    public async Task<IReadOnlyList<EventResponse>> ListEventByStoreIdAsync(Guid storeId, CancellationToken cancellationToken)
    {
        var cacheKey = EventStoreIdCacheKey(storeId);
        var cachedStore = await _cache.GetStringAsync(cacheKey, cancellationToken);

        if (!string.IsNullOrEmpty(cachedStore))
            return JsonSerializer.Deserialize<IReadOnlyList<EventResponse>>(cachedStore) ?? [];

        Store? store = await _storeRepository.GetByIdAsync(storeId, cancellationToken);

        if (store is null)
        {
            Notify(
                "StoreId",
                "A loja informada não foi encontrada."
            );

            return [];
        }

        IReadOnlyList<Event> events = await _repository.ListByStoreIdAsync(store.Id, cancellationToken);

        var response = events.ToResponseList();

        await _cache.SetStringAsync(
            cacheKey,
            JsonSerializer.Serialize(response),
            new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5)
            },
            cancellationToken);

        return response;
    }

    public async Task<EventResponse?> CreateEventAsync(CreateEventRequest request, CancellationToken cancellationToken)
    {
        var store = await _storeRepository.GetByIdAsync(request.ResponsibleStoreId, cancellationToken);

        if (store is null)
        {
            Notify(
                "ResponsibleStoreId",
                "A loja informada não foi encontrada."
            );

            return null;
        }

        if (!store.CheckIsOwnedBy(_currentUser.UserId))
        {
            Notify(
                "EventAccessDenied",
                "Você não tem permissão para criar o evento para essa loja."
            );

            return null;
        }

        Address newAddress = new Address(
            request.Address.Cep,
            request.Address.Street,
            request.Address.Neighborhood,
            request.Address.City,
            request.Address.StateCode,
            request.Address.State,
            request.Address.Complement
        );

        Event newEvent = new Event(
            request.Banner,
            request.Name,
            request.Description,
            request.OrganizerName,
            newAddress,
            request.StartDate,
            request.EndDate,
            request.ResponsibleStoreId
        );

        _repository.Add(newEvent);

        var success = await CommitAsync(cancellationToken);

        if (!success)
            return null;

        await _cache.RemoveAsync(
            EventStoreIdCacheKey(store.Id),
            cancellationToken);

        return newEvent.ToResponse();
    }
}
