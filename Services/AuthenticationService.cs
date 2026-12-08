
using System.Collections.Generic;
using UmodziBankATM.Data;
using UmodziBankATM.Models;

namespace UmodziBankATM.Services
{
    public class AuthenticationService
    {
        
        private readonly AccountRepository accountRepository;

        // Tracks failed PIN attempts for each account.
        private readonly Dictionary<string, int> failedAttempts;

        private const int MAX_ATTEMPTS = 3;

       
    }
}
