// Copyright (c) 2007 - 2025 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace ServiceOuterInnerResourcePlugin.Messages;

public class eFormCompleted
{
    public int caseId { get; protected set; }
    public int checkId { get; protected set; }

    public eFormCompleted(int caseId, int checkId)
    {
        this.caseId = caseId;
        this.checkId = checkId;
    }
}