using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mugen.Core
{
    public class State<T> where T : Enum, new()
    {
        // State Attributes
        //public T CurState => _state;
        public T CurState { get; private set; }
        private T _prevState;

        private Action[] _onStates = [];
        private Action[] _offStates = [];

        public Action? OnChangeState = null;
        public Action? OnSetState = null;
        public State()
        {
            // Grâce à la contrainte new(), on peut instancier T
            CurState = new T();
            _prevState = new T();
        }
        public State(T startState)
        {
            CurState = startState;
            _prevState = startState;

            var nbStates = Enum.GetValues(typeof(T)).Length;

            _onStates = new Action[nbStates];
            _offStates = new Action[nbStates];
        }

        // --- Manage States
        //protected void InitStates(int nbStates)
        //{
        //    _onStates = new Action[nbStates];
        //    _offStates = new Action[nbStates];
        //}
        public bool Is(T State)
        {
            return CurState.Equals(State);
        }
        public void On(T State, Action onActionState)
        {
            int state = Convert.ToInt32(State);
            if (state < 0 || state >= _onStates.Length)
                return;

            _onStates[state] += onActionState;
        }
        public void Off(T State, Action offActionState)
        {
            int state = Convert.ToInt32(State);
            if (state < 0 || state >= _offStates.Length)
                return;

            _offStates[state] += offActionState;
        }
        public void SetState(T state)
        {
            CurState = state;
        }
        public void Set(T state)
        {
            //int state = Convert.ToInt32(State);
            // Exit previous state
            Off(CurState);
            // change state to new state , save previous state
            _prevState = CurState;
            CurState = state;
            // Enter new state
            On(CurState);

            OnSetState?.Invoke();
        }
        /// <summary>
        /// Change state only if different than current state
        /// </summary>
        /// <param name="state"></param>
        public void Change(T State)
        {
            int state = Convert.ToInt32(State);
            if (Convert.ToInt32(CurState) != state)
            {
                Set(State);
            }

            OnChangeState?.Invoke();
        }
        public T GetState()
        {
            return CurState;
        }
        public void BackState()
        {
            Change(_prevState);
        }
        private void Off(T State)
        {
            int state = Convert.ToInt32(State);
            if (state < 0 || state >= _onStates.Length)
                return;

            if (_offStates[state] != null)
                _offStates[state]();
        }
        private void On(T State)
        {
            int state = Convert.ToInt32(State);
            if (state < 0 || state >= _onStates.Length)
                return;
            if (_onStates[state] != null)
                _onStates[state]();
        }
        //protected virtual void RunState(GameTime gameTime) { }
    }
}
