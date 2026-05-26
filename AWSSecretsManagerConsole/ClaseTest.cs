using AWSSecretsManagerConsole.Models;

namespace AWSSecretsManagerConsole
{
    public class ClaseTest
    {
        private KeysModel keys;

        public ClaseTest(KeysModel keys)
        {
            this.keys = keys;
        }

        public string GetApiKey()
        {
            return keys.Api;
        }
    }
}