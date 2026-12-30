// Copyright (c) 2007 - 2025 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace ServiceOuterInnerResourcePlugin.Installers;

/// <summary>
/// The one place the tenant-specific Rebus queue names are defined. The error queue must be
/// per tenant: Rebus' default shared "error" queue would mix every tenant's failed message
/// bodies on the shared RabbitMQ cluster.
/// </summary>
public static class RebusQueueNames
{
    private const string Endpoint = "eform-service-outer-inner-resource-plugin";

    public static string InputQueue(string customerNo) => $"{customerNo}-{Endpoint}";

    public static string ErrorQueue(string customerNo) => $"{InputQueue(customerNo)}-error";
}
