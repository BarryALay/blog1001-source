namespace PHPBridge.Engine
{
    internal class ServerState
    {
        private int counter = 0;
        public int Counter
        {
            get => counter; 
            set => counter = value;
        }

        public int IncrementCounter() => ++counter;
        public int DecrementCounter() => --counter;
    }
}
