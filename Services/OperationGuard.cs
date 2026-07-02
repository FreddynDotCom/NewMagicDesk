namespace NewMagicDesk.Services
{
    /// <summary>
    /// Impede que o usuário cancele (Ctrl+C) operações críticas em andamento,
    /// como troca/salvamento de perfil de áudio.
    /// </summary>
    public static class OperationGuard
    {
        public static bool IsBusy { get; private set; }
        private static bool _initialized;

        public static void Initialize()
        {
            if (_initialized) return;
            _initialized = true;

            Console.CancelKeyPress += (s, e) =>
            {
                if (IsBusy)
                    e.Cancel = true;
            };
        }

        public static async Task RunAsync(Func<Task> action)
        {
            IsBusy = true;
            try
            {
                await action();
            }
            finally
            {
                IsBusy = false;
            }
        }
    }
}