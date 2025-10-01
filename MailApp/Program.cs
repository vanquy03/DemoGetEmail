using MailKit.Net.Imap;
using MailKit.Search;


class Program
{
    const string GmailHost = "imap.gmail.com";
    const int GmailPort = 993;
    const string UserName = "inushop25@gmail.com";
    const string AppPassword = "w k l m l r q v i e p n a l a v";

    static void Main(string[] args)
    {
        try
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            using (var client = new ImapClient())
            {
                client.Connect(GmailHost, GmailPort, true);

                client.Authenticate(UserName, AppPassword);

                client.Inbox.Open(MailKit.FolderAccess.ReadOnly);
                int totalMessages = client.Inbox.Count;
                int unreadMessages = client.Inbox.Unread;

                DateTime toDate = DateTime.UtcNow;
                DateTime fromDate = toDate.AddDays(-1);
                toDate = toDate.AddMinutes(1);
                string subject = "kessokuhokan";
                string receiver = "quycv@vnext.vn";

                var searchQuery = SearchQuery.And(
                    SearchQuery.FromContains(receiver),
                    SearchQuery.SubjectContains(subject)
                );

                searchQuery = SearchQuery.And(searchQuery, SearchQuery.SentSince(fromDate));

                var uids = client.Inbox.Search(searchQuery);
                // LOG Ranh giới tìm kiếm (UTC)
                Console.WriteLine($"--- RANH GIỚI TÌM KIẾM ---");
                Console.WriteLine($"[FROM (UTC)]: {fromDate}");
                Console.WriteLine($"[TO (UTC)]: {toDate}");
                Console.WriteLine($"---------------------------");

                if (uids.Count == 0)
                {
                    Console.WriteLine("Không có email nào");
                }
                else
                {
                    foreach (var uid in uids)
                    {
                        var message = client.Inbox.GetMessage(uid);
                        // LOG GIỜ EMAIL DƯỚI DẠNG UTC (Thời gian server dùng để so sánh)
                        Console.WriteLine($"[EMAIL TIME (BUỘC UTC)]: {message.Date.ToUniversalTime()}");

                        // Bạn có thể in thêm giờ địa phương để dễ đọc
                        Console.WriteLine($"[EMAIL TIME (LOCAL)]: {message.Date.ToLocalTime()}");
                        string body = message.TextBody;

                        var list = ExtractIDsFromBody(body);
                        Console.WriteLine("====");
                        list.ForEach(a => Console.WriteLine(a));
                    }
                }

                client.Disconnect(true);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
            Console.WriteLine(ex.StackTrace);
        }
    }

    private static List<string> ExtractIDsFromBody(string body)
    {
        string trimmedBody = body.Trim();
        if (string.IsNullOrEmpty(trimmedBody))
        {
            return new List<string>();
        }

        int lastColonIndex = trimmedBody.LastIndexOf(':');

        if (lastColonIndex == -1)
        {
            return new List<string>();
        }

        string idListString = trimmedBody.Substring(lastColonIndex + 1);

        string[] idsArray = idListString.Split(
             ',',
             StringSplitOptions.RemoveEmptyEntries
        );

        List<string> cleanedIds = idsArray
            .Select(id => id.Trim())
            .Where(id => !string.IsNullOrEmpty(id))
            .ToList();

        // chỉ lấy id thứ 1 và 3
        List<string> resultList = new List<string>();

        if (cleanedIds.Count > 0)
        {
            resultList.Add(cleanedIds[0]);
        }

        if (cleanedIds.Count > 2)
        {
            resultList.Add(cleanedIds[2]);
        }

        return resultList;
    }

}