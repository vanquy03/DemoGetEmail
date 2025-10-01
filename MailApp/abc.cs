//using Google.Apis.Auth.OAuth2;
//using Google.Apis.Gmail.v1;
//using Google.Apis.Gmail.v1.Data;
//using Google.Apis.Services;
//using Google.Apis.Util.Store;
//using System.Text;

//class Program
//{
//    static string[] Scopes = { GmailService.Scope.GmailReadonly };
//    static string ApplicationName = "MailScanner";

//    static void Main(string[] args)
//    {
//        try
//        {
//            Console.OutputEncoding = System.Text.Encoding.UTF8;
//            UserCredential credential;

//            using (var stream =
//                new FileStream("credentials.json", FileMode.Open, FileAccess.Read))
//            {
//                string credPath = "token.json";
//                credential = GoogleWebAuthorizationBroker.AuthorizeAsync(
//                    GoogleClientSecrets.Load(stream).Secrets,
//                    Scopes,
//                    "user",
//                    CancellationToken.None,
//                    new FileDataStore(credPath, true)).Result;
//                Console.WriteLine("Credential file saved to: " + credPath);
//            }

//            // Khởi tạo service Gmail API
//            var service = new GmailService(new BaseClientService.Initializer()
//            {
//                HttpClientInitializer = credential,
//                ApplicationName = ApplicationName,
//            });

//            DateTime today = DateTime.UtcNow.Date.AddHours(12);            
//            DateTime yesterday = today.AddDays(-1).AddHours(12);     
//            long after = ((DateTimeOffset)yesterday).ToUnixTimeSeconds();
//            long before = ((DateTimeOffset)today).ToUnixTimeSeconds();
//            string subject = "kessokuhokan";
//            string receiver = "quycv@vnext.vn";
            
//            // chỉnh query
//            string query = $"subject:{subject} from:{receiver} after:{after} before:{before}";

//            var request = service.Users.Messages.List("me");
//            request.Q = query;
//            var messagesResponse = request.Execute();

//            if (messagesResponse.Messages == null || messagesResponse.Messages.Count == 0)
//            {
//                Console.WriteLine("Không có email nào");
//            }
//            else
//            {
//                foreach (var msg in messagesResponse.Messages)
//                {
//                    var emailInfoReq = service.Users.Messages.Get("me", msg.Id);
//                    var emailInfoResponse = emailInfoReq.Execute();

//                    string body = GetMessageBody(emailInfoResponse.Payload);
                    
//                    // ở đây lấy đc list id
//                    var list = ExtractIDsFromBody(body);
//                    Console.WriteLine("====");
//                    list.ForEach(a => Console.WriteLine(a.ToString()));
//                }
//            }
//        }
//        catch (Exception ex)
//        {
//            Console.WriteLine("Error: " + ex.Message);
//            Console.WriteLine(ex.StackTrace);
//        }
//    }

//    static string GetMessageBody(MessagePart payload)
//    {
//        string body = "";

//        if (payload.Parts == null && payload.Body != null && payload.Body.Data != null)
//        {
//            body = DecodeBase64(payload.Body.Data);
//        }
//        else if (payload.Parts != null)
//        {
//            foreach (var part in payload.Parts)
//            {
//                if (part.MimeType == "text/plain" && part.Body?.Data != null)
//                {
//                    body += DecodeBase64(part.Body.Data);
//                }
//            }
//        }

//        return body;
//    }

//    // giải mã Base64Url
//    static string DecodeBase64(string base64Input)
//    {
//        string base64 = base64Input.Replace("-", "+").Replace("_", "/");
//        switch (base64.Length % 4)
//        {
//            case 2: base64 += "=="; break;
//            case 3: base64 += "="; break;
//        }
//        var bytes = Convert.FromBase64String(base64);
//        return Encoding.UTF8.GetString(bytes);
//    }

//    // hàm lấy id từ body
//    private static List<string> ExtractIDsFromBody(string body)
//    {
//        string trimmedBody = body.Trim();
//        if (string.IsNullOrEmpty(trimmedBody))
//        {
//            return new List<string>();
//        }
        
//        int lastColonIndex = trimmedBody.LastIndexOf(':');

//        // nếu ko có ':' thì return 
//        if (lastColonIndex == -1)
//        {
//            return new List<string>();
//        }

//        // lấy phần đăng sau ':' cuối
//        string idListString = trimmedBody.Substring(lastColonIndex + 1);

//        string[] idsArray = idListString.Split(
//             ',',
//            StringSplitOptions.RemoveEmptyEntries
//        );

//        List<string> cleanedIds = idsArray
//            .Select(id => id.Trim())
//            .Where(id => !string.IsNullOrEmpty(id))
//            .ToList();

//        // lấy id thứ 1 và 3
//        List<string> resultList = new List<string>();

//        if (cleanedIds.Count > 0)
//        {
//            resultList.Add(cleanedIds[0]);
//        }

//        if (cleanedIds.Count > 2)
//        {
//            resultList.Add(cleanedIds[2]);
//        }

//        return resultList;
//    }
//}
