using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EW.Duenna.States
{
    class StateFactory
    {
        private StateConstructorData data;

        public State Armed
            => new BatonArmedState(data);

        public State Running 
            => new BatonRunningState(data);

        public State Crashed 
            => new CrashedState(data);

        public State End 
            => new EndState(data);

        public State PreBaton 
            => new PreBatonState(data);

        public StateFactory(StateConstructorData data)
        {
            this.data = data;
        }
    }
}
