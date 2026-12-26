using System.Collections.Generic;
using System.Text.Json;
using Shouldly;

using SparkPostFun.Accounts;
using SparkPostFun.Infrastructure;
using Xunit;

namespace SparkPostFun.Tests.Serialization
{
    public class SubaccountSerializationTest
    {
           [Fact]
    public void CreateSubaccount_request_returns_expected_result()
    {
        var request = new CreateSubaccount("Sparkle Ponies")
        {
            KeyLabel = "API Key for Sparkle Ponies Subaccount",
            KeyGrants = new List<string>
            {
                "smtp/inject",
                "sending_domains/manage",
                "message_events/view",
                "suppression_lists/manage",
                "tracking_domains/view",
                "tracking_domains/manage",
                "webhooks/modify",
                "webhooks/view"
            },
            KeyValidIps = new List<string>(),
            IpPool = string.Empty,
            Options = new SubaccountOptions
            {
                Deliverability = true
            }
        };

        var json = JsonSerializer.Serialize(request, JsonSerializerOptionsExtensions.DefaultJsonSerializerOptions());
        /* expected
            {
              "name": "Sparkle Ponies",
              "key_label": "API Key for Sparkle Ponies Subaccount",
              "key_grants": [
                "smtp/inject",
                "sending_domains/manage",
                "message_events/view",
                "suppression_lists/manage",
                "tracking_domains/view",
                "tracking_domains/manage",
                "webhooks/modify",
                "webhooks/view"
              ],
              "key_valid_ips": [],
              "ip_pool": "",
              "options": {
                "deliverability": true
              }
            }
        */

        var obj = JsonSerializer.Deserialize<JsonElement>(json, JsonSerializerOptionsExtensions.DefaultJsonSerializerOptions());
        obj.GetProperty("name").GetString().ShouldBe("Sparkle Ponies");
        obj.GetProperty("key_label").GetString().ShouldBe("API Key for Sparkle Ponies Subaccount");
        obj.GetProperty("key_grants")[0].GetString().ShouldBe("smtp/inject");
        obj.GetProperty("key_grants")[1].GetString().ShouldBe("sending_domains/manage");
        obj.GetProperty("key_grants")[2].GetString().ShouldBe("message_events/view");
        obj.GetProperty("key_grants")[3].GetString().ShouldBe("suppression_lists/manage");
        obj.GetProperty("key_grants")[4].GetString().ShouldBe("tracking_domains/view");
        obj.GetProperty("key_grants")[5].GetString().ShouldBe("tracking_domains/manage");
        obj.GetProperty("key_grants")[6].GetString().ShouldBe("webhooks/modify");
        obj.GetProperty("key_grants")[7].GetString().ShouldBe("webhooks/view");
        
        obj.GetProperty("key_valid_ips").GetArrayLength().ShouldBe(0);
        obj.GetProperty("ip_pool").GetString().ShouldBeEmpty();
        obj.GetProperty("options").GetProperty("deliverability").GetBoolean().ShouldBe(true);
    }

    [Fact]
    public void UpdateSubaccount_request_returns_expected_result()
    {
        var request = new UpdateSubaccount
        {
            Name = "Hey Joe! Garrage and Parts",
            Status = SubaccountStatus.Suspended,
            IpPool = string.Empty
        };

        var json = JsonSerializer.Serialize(request, JsonSerializerOptionsExtensions.DefaultJsonSerializerOptions());
        /* expected
            {
              "name": "Hey Joe! Garage and Parts",
              "status": "suspended",
              "ip_pool": ""
            }
        */

        var obj = JsonSerializer.Deserialize<JsonElement>(json, JsonSerializerOptionsExtensions.DefaultJsonSerializerOptions());
        obj.GetProperty("name").GetString().ShouldBe("Hey Joe! Garrage and Parts");
        obj.GetProperty("status").GetString().ShouldBe("suspended");
        obj.GetProperty("ip_pool").GetString().ShouldBeEmpty();
    }

    [Fact]
    public void UpdateSubaccount_request2_returns_expected_result()
    {
        var request = new UpdateSubaccount
        {
            Options = new SubaccountOptions
            {
                Deliverability = true
            }
        };

        var json = JsonSerializer.Serialize(request, JsonSerializerOptionsExtensions.DefaultJsonSerializerOptions());
        /* expected
            {
              "options": {
                "deliverability": true
              }
            }
        */

        var obj = JsonSerializer.Deserialize<JsonElement>(json, JsonSerializerOptionsExtensions.DefaultJsonSerializerOptions());
    obj.GetProperty("options").GetProperty("deliverability").GetBoolean().ShouldBe(true);
    }

        [Fact]
        public void Account_request_returns_expected_result()
        {
            var subaccount = new Subaccount
            {
                Id = 123,
                Name = "Joes Garage",
                Status = SubaccountStatus.Active,
                ComplianceStatus = "active",
                IpPool = "assigned_ip_pool",
                Options = new SubaccountOptions
                {
                    Deliverability = false
                }
            };

            const string json = 
                """
                {
                    "id": 123,
                    "name": "Joes Garage",
                    "status": "active",
                    "compliance_status": "active",
                    "ip_pool": "assigned_ip_pool",
                    "options": {
                        "deliverability": false
                    }
                }
                """;

            var response = JsonSerializer.Deserialize<Subaccount>(json, JsonSerializerOptionsExtensions.DefaultJsonSerializerOptions());

            response.ShouldBeEquivalentTo(subaccount);
        }

        [Fact]
        public void CreateSubaccount_response_returns_expected_result()
        {
            const string json = 
                """
                {
                  "results": {
                    "subaccount_id": 888,
                    "key": "cf806c8c472562ab98ad5acac1d1b06cbd1fb438",
                    "label": "API Key for Sparkle Ponies Subaccount",
                    "short_key": "cf80"
                  }
                }
                """;

            var response = JsonSerializer.Deserialize<CreateSubaccountResponse>(json, JsonSerializerOptionsExtensions.DefaultJsonSerializerOptions());

            response!.Results.SubaccountId.ShouldBe(888);
            response!.Results.Key.ShouldBe("cf806c8c472562ab98ad5acac1d1b06cbd1fb438");
            response!.Results.Label.ShouldBe("API Key for Sparkle Ponies Subaccount");
            response!.Results.ShortKey.ShouldBe("cf80");

        }

        [Fact]
        public void RetrieveSubaccount_response_returns_expected_result()
        {
            const string json = 
                """
                {
                  "results": {
                    "id": 123,
                    "name": "Joes Garage",
                    "status": "active",
                    "compliance_status": "active",
                    "ip_pool": "assigned_ip_pool",
                    "options": {
                      "deliverability": false
                    }
                  }
                }
                """;

            var response = JsonSerializer.Deserialize<RetrieveSubaccountResponse>(json, JsonSerializerOptionsExtensions.DefaultJsonSerializerOptions());

            response!.Results.Id.ShouldBe(123);
            response!.Results.Name.ShouldBe("Joes Garage");
            response!.Results.Status.ShouldBe(SubaccountStatus.Active);
            response!.Results.ComplianceStatus.ShouldBe("active");
            response!.Results.IpPool.ShouldBe("assigned_ip_pool");
            response!.Results.Options!.Deliverability.ShouldBe(false);
        }

        [Fact]
        public void UpdateSubaccount_response_returns_expected_result()
        {
            var json = "{                  " +
                       "  \"results\": {   " +
                       "    \"message\": \"Successfully updated subaccount information\" " +
                       "  }                " +
                       "}                  ";

            var response = JsonSerializer.Deserialize<UpdateSubaccountResponse>(json, JsonSerializerOptionsExtensions.DefaultJsonSerializerOptions());

            response!.Results.Message.ShouldBe("Successfully updated subaccount information");
        }

        [Fact]
        public void ListSubaccounts_response_returns_expected_result()
        {
            const string json =
                """
                {
                  "results": [
                    {
                      "id": 123,
                      "name": "Joe's Garage",
                      "status": "active",
                      "ip_pool": "my_ip_pool",
                      "compliance_status": "active",
                      "options": {
                        "deliverability": true
                      }
                    },
                    {
                      "id": 456,
                      "name": "SharkPost",
                      "status": "active",
                      "compliance_status": "active",
                      "options": {
                        "deliverability": true
                      }
                    },
                    {
                      "id": 789,
                      "name": "Dev Avocado",
                      "status": "suspended",
                      "compliance_status": "active",
                      "options": {
                        "deliverability": true
                      }
                    }
                  ]
                }
                """;

            var response = JsonSerializer.Deserialize<ListSubaccountsResponse>(json, JsonSerializerOptionsExtensions.DefaultJsonSerializerOptions());

            response!.Results[0].Id.ShouldBe(123);
            response!.Results[0].Name.ShouldBe("Joe's Garage");
            response!.Results[0].Status.ShouldBe(SubaccountStatus.Active);
            response!.Results[0].Options!.Deliverability.ShouldBe(true);

            response!.Results[1].Id.ShouldBe(456);
            response!.Results[1].Name.ShouldBe("SharkPost");
            response!.Results[1].Status.ShouldBe(SubaccountStatus.Active);
            response!.Results[1].Options!.Deliverability.ShouldBe(true);

            response!.Results[2].Id.ShouldBe(789);
            response!.Results[2].Name.ShouldBe("Dev Avocado");
            response!.Results[2].Status.ShouldBe(SubaccountStatus.Suspended);
            response!.Results[2].Options!.Deliverability.ShouldBe(true);
        }

        [Fact]
        public void RetrieveSubaccountSummary_response_returns_expected_result()
        {
            const string json =
                """
                {
                  "results": {
                    "total": 46
                  }
                }
                """;

            var response = JsonSerializer.Deserialize<RetrieveSubaccountsSummaryResponse>(json, JsonSerializerOptionsExtensions.DefaultJsonSerializerOptions());

            response!.Results.Total.ShouldBe(46);
        }
    }
}