// Copyright (c) 2007 - 2025 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using Castle.MicroKernel.Registration;
using Castle.MicroKernel.SubSystems.Configuration;
using Castle.Windsor;
using Rebus.Handlers;
using ServiceOuterInnerResourcePlugin.Handlers;
using ServiceOuterInnerResourcePlugin.Messages;

namespace ServiceOuterInnerResourcePlugin.Installers;

public class RebusHandlerInstaller : IWindsorInstaller
{
    public void Install(IWindsorContainer container, IConfigurationStore store)
    {
        container.Register(Component.For<IHandleMessages<eFormCompleted>>().ImplementedBy<eFormCompletedHandler>().LifestyleTransient());
        container.Register(Component.For<IHandleMessages<CheckAllCases>>().ImplementedBy<CheckAllCasesHandler>().LifestyleTransient());
    }
}