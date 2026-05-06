using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HWCS7P2 {
    struct Card : IPay {
        private string _number, _date, _ownerFullName, _cvcCode;

        public string Name { get; set; }
        public double Sum { get; set; }
    }
}
