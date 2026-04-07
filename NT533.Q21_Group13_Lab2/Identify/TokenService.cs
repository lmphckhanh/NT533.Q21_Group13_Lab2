using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NT533.Q21_Group13_Lab2.Identify
{
    internal class TokenService
    {
        public async Task<(bool, string)> GetTokenAsync(string username, string password)
        {
            string name = username;
            string pass = password;

            AuthService auth = new AuthService();

            (bool success, string message) result = await auth.PostLoginAsync(name, pass);

            return (result.success, result.message);
        }
    }
}
