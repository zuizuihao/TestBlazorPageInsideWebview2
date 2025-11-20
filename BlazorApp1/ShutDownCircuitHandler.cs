#nullable enable
using System;
using System.Collections.Concurrent;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components.Server.Circuits;
using Microsoft.Extensions.Logging;

namespace BlazorApp1;

public class ShutDownCircuitHandler : CircuitHandler
{
	public ShutDownCircuitHandler(
		ILogger<ShutDownCircuitHandler> logger)
	{
		this.logger = logger;
	}

	readonly ILogger<ShutDownCircuitHandler> logger;
	readonly ConcurrentDictionary<string, byte> openCircuits = new();
	readonly SemaphoreSlim semaphore = new SemaphoreSlim(1, 1);

	public override Task OnCircuitOpenedAsync(Circuit circuit, CancellationToken cancellationToken)
	{
		openCircuits.TryAdd(circuit.Id, 0);
		logger.LogInformation($"Circuit opened ({circuit.Id})");
		return Task.CompletedTask;
	}

	public override async Task OnCircuitClosedAsync(Circuit? circuit, CancellationToken cancellationToken)
	{
		var circuitId = circuit?.Id ?? string.Empty;
		logger.LogInformation($"Circuit closed ({circuitId})");

		try
		{
			await semaphore.WaitAsync(cancellationToken);
			openCircuits.TryRemove(circuitId, out _);
			
			if (openCircuits.Count == 0)
			{
				logger.LogInformation("No circuits connected, shutting down application");
			}
		}
		finally
		{
			semaphore.Release();
		}
	}

	public override Task OnConnectionDownAsync(Circuit circuit, CancellationToken cancellationToken)
	{
		logger.LogInformation($"Circuit connection down ({circuit.Id})");
		return Task.CompletedTask;
	}
}
