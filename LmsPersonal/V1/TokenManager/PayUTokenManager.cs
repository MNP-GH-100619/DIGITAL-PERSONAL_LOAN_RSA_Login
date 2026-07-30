using DataAccessLibrary;
using LMSAPI.V1.Models;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using static GlobalValues.GlobalVariables;

namespace LMSAPI.V1.TokenManager
{
    public class PayUTokenManager
    {
        public string ComputeSHA512(string s)
        {
            StringBuilder sb = new StringBuilder();
            byte[] hashValue;
            using (SHA512 sha512 = SHA512.Create())
            {
                hashValue = sha512.ComputeHash(Encoding.UTF8.GetBytes(s));
                foreach (byte b in hashValue)
                {
                    sb.Append($"{b:X2}");
                }
            }

            return Convert.ToString(sb);
        }

        //public static void Main()
        //{
        //    string hashValue = ComputeSHA512("Some string");
        //    Console.WriteLine(hashValue);
        //}

        //public string CreateHash(string key, string txnid,decimal amount, string prdinfo, string firstname, string email)
        //{
        //    var tokenString = "";
        //    try
        //    {
        //                var secretKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("myEncryptionKey@143#"));

        //                var signinCredentials = new SigningCredentials(secretKey, SecurityAlgorithms.Sha512);
        //                var claims = new List<Claim>
        //                    {
        //                    new Claim(ClaimTypes.Name, branchID + ",'" + employeeID+"',"+generateOTP())
        //                };
        //                   var tokeOptions = new JwtSecurityToken(
        //                   issuer: "http://localhost:5000",
        //                   audience: "http://localhost:5000",
        //                   claims: claims,
        //                   notBefore: DateTime.Now,
        //                   signingCredentials: signinCredentials
        //                   );
        //                 tokenString = new JwtSecurityTokenHandler().WriteToken(tokeOptions);
        //    }
        //    catch (Exception e) { }

        //    return tokenString;
        //}
        private string generateOTP()
        {
            int lenthofpass = 6;
            string allowedChars = "";
            allowedChars = "1,2,3,4,5,6,7,8,9,0,";
            char[] sep = new[] { ',' };
            string[] arr = allowedChars.Split(sep);
            string otpString = "";
            string temp = "";
            Random rand = new Random();
            for (int i = 0; i <= lenthofpass - 1; i++)
            {
                temp = arr[rand.Next(0, arr.Length)];
                otpString += temp;
            }
            return otpString;
        }
    }

}
