// Copyright 2022 Valters Melnalksnis
// Licensed under the Apache License 2.0.
// See LICENSE file in the project root for full license information.

using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace VMelnalksnis.PaperlessDotNet.Serialization;

/// <summary>Base class for simple CRUD resource clients that share GetAll/Get/Create/Delete patterns.</summary>
/// <typeparam name="TResource">The resource type returned by the API.</typeparam>
/// <typeparam name="TCreation">The DTO type used when creating a resource.</typeparam>
internal abstract class CrudClientBase<TResource, TCreation>
	where TResource : class
	where TCreation : class
{
	private readonly HttpClient _httpClient;
	private readonly JsonSerializerOptions _options;

	protected CrudClientBase(HttpClient httpClient, PaperlessJsonSerializerOptions serializerOptions)
	{
		_httpClient = httpClient;
		_options = serializerOptions.Options;
	}

	/// <summary>Gets the URI for the resource collection endpoint.</summary>
	protected abstract Uri ListUri { get; }

	/// <summary>Gets the URI for the resource collection endpoint with a specific page size.</summary>
	protected abstract Uri GetPagedUri(int pageSize);

	/// <summary>Gets the URI for a specific resource by id.</summary>
	protected abstract Uri GetIdUri(int id);

	public IAsyncEnumerable<TResource> GetAll(CancellationToken cancellationToken = default)
	{
		return _httpClient.GetPaginated(ListUri, _options.GetTypeInfo<PaginatedList<TResource>>(), cancellationToken);
	}

	public IAsyncEnumerable<TResource> GetAll(int pageSize, CancellationToken cancellationToken = default)
	{
		return _httpClient.GetPaginated(GetPagedUri(pageSize), _options.GetTypeInfo<PaginatedList<TResource>>(), cancellationToken);
	}

	public Task<TResource?> Get(int id, CancellationToken cancellationToken = default)
	{
		return _httpClient.GetFromJsonAsync(GetIdUri(id), _options.GetTypeInfo<TResource>(), cancellationToken);
	}

	public Task<TResource> Create(TCreation creation, CancellationToken cancellationToken = default)
	{
		return _httpClient.PostAsJsonAsync(
			ListUri,
			creation,
			_options.GetTypeInfo<TCreation>(),
			_options.GetTypeInfo<TResource>(),
			cancellationToken);
	}

	public async Task Delete(int id, CancellationToken cancellationToken = default)
	{
		using var response = await _httpClient.DeleteAsync(GetIdUri(id), cancellationToken).ConfigureAwait(false);
		await response.EnsureSuccessStatusCodeAsync().ConfigureAwait(false);
	}
}
