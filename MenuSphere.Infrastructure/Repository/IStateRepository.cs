using System;
using System.Collections.Generic;
using System.Security.Cryptography.Pkcs;
using System.Text;

namespace MenuSphere.Infrastructure.Repository
{
    public interface IStateRepository
    {
        public void Setval(string key, string value);
        public string Getvalue(string key);
       public void Remove(string key);
    }
}
