// Copyright (c) Com2uS Platform Corp. All rights reserved.

using System;
using System.Threading;
using System.Threading.Tasks;
using Hive.Axyl.Samples.Recipes;

namespace Hive.Axyl.Samples.RecipeExamples
{
    /// <summary>
    /// Shows how to end a session and clean up its saved session data only when SessionCleared is true.
    /// </summary>
    /// <remarks>
    /// SessionCleared is also true when the call failed without a verdict from the server (a network
    /// failure, a timeout, a 5xx or 429), because the player asked to log out. Delete the saved auto-login
    /// data then too, so the next launch does not sign the same player back in.
    /// </remarks>
    public static class LogoutExample
    {
        public static async Task<LogoutOutcome> RunAsync(CancellationToken cancellationToken = default)
        {
            // APP: serialize login/logout and remember which account this operation belongs to.
            var outcome = await new LogoutRecipe().LogoutAsync(cancellationToken);
            if (outcome.SessionCleared)
            {
                // APP: when the saved PlayerId is the account this logout ended, delete that
                // account's saved auto-login data (access token, refresh token, player id, expiry)
                // and navigate to login. Keep guestToken, guestPlayerId and deviceKey: they are how
                // a guest account comes back. A newly signed-in account's data stays too.
                // This may also be true when the call failed without a server verdict, or when
                // cancellation arrived after the server-side logout.
            }
            switch (outcome.Status)
            {
                case LogoutStatus.Success:
                    // The server ended the session. SessionCleared governs local persistence.
                    break;
                case LogoutStatus.BusinessOutcome:
                    // APP: explain the named refusal, e.g. GuestSignoutBlocked. Keep the session.
                    break;
                default:
                    // APP: log only Error.Code, Error.TraceId when it has a value, and FailedStep.
                    // Error.Message and the raw response can carry server text or credentials.
                    break;
            }
            return outcome;
        }
    }
}
