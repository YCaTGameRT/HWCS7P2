using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HWCS7P2 {
    class Purchase<T> where T : IPay {
        string _phoneNumber;
        T _paymentMethod;
        double _sum;

        public string Info() {
            return $"Номер телефона: {_phoneNumber}\nСумма покупки: {_sum}\nИнформация об оплате: {_paymentMethod}\n";
        }
    }
}
