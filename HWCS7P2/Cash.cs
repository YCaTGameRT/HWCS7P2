using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HWCS7P2 {
    struct Cash : IPay {
        private double _change;

        public string Name { get; set; }
        public double Sum { get; set; }
    }
}
