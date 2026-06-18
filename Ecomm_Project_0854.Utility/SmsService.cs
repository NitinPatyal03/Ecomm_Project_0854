using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;
using Twilio;
using Twilio.Rest.Api.V2010.Account;
using Twilio.Types;

namespace Ecomm_Project_0854.Utility
{
    public class SmsService
    {
        private readonly IConfiguration _config;

        public SmsService(IConfiguration config)
        {
            _config = config;
        }

        public async Task Send(string to, string msg)
        {
            TwilioClient.Init(
              _config["Twilio:AccountSid"],
              _config["Twilio:AuthToken"]
            );

            await MessageResource.CreateAsync(
              body: msg,
              from: new PhoneNumber(_config["Twilio:FromNumber"]),
              to: new PhoneNumber(to)
            );
        }
    }
}