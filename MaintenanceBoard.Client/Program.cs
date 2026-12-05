using System.Net.Http.Json;
using MaintenanceBoard.Client.Models;
using Microsoft.AspNetCore.SignalR.Client;

var apiBaseUrl = (Environment.GetEnvironmentVariable("API_BASE_URL")
    ?? "http://localhost:5000").TrimEnd('/');

using var httpClient = new HttpClient
{
    BaseAddress = new Uri(apiBaseUrl + "/")
};

await using var connection = new HubConnectionBuilder()
    .WithUrl(apiBaseUrl + "/hubs/repairs")
    .WithAutomaticReconnect()
    .Build();

connection.On<RepairItem>("RepairCreated", item =>
{
    Console.WriteLine($"\n[NEW] {item.Id} - {item.Title}");
});

connection.On<DeletedRepair>("RepairDeleted", item =>
{
    Console.WriteLine($"\n[DELETED] {item.Id}");
});

try
{
    await connection.StartAsync();
    Console.WriteLine($"Đã kết nối SignalR: {apiBaseUrl}/hubs/repairs");
}
catch (Exception ex)
{
    Console.WriteLine($"Không thể kết nối SignalR: {ex.Message}");
    return;
}

Console.WriteLine();
Console.WriteLine("Nhập nội dung yêu cầu sửa chữa để tạo mới.");
Console.WriteLine("Lệnh: /delete <id> để xóa, /exit để thoát.");
Console.WriteLine("------------------------------------------------");

while (true)
{
    Console.Write("> ");
    var input = Console.ReadLine();

    if (input is null)
        continue;

    if (input.Equals("/exit", StringComparison.OrdinalIgnoreCase))
        break;

    if (input.StartsWith("/delete ", StringComparison.OrdinalIgnoreCase))
    {
        var idText = input[8..].Trim();

        if (!int.TryParse(idText, out var id) || id <= 0)
        {
            Console.WriteLine("ID không hợp lệ.");
            continue;
        }

        try
        {
            var response = await httpClient.DeleteAsync($"api/repairs/{id}");
            if (response.IsSuccessStatusCode)
                Console.WriteLine($"Đã gửi yêu cầu xóa ID {id}.");
            else if ((int)response.StatusCode == 404)
                Console.WriteLine("Không tìm thấy yêu cầu cần xóa (404).");
            else
                Console.WriteLine($"Lỗi máy chủ: {(int)response.StatusCode}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Không gọi được API: {ex.Message}");
        }

        continue;
    }

    if (string.IsNullOrWhiteSpace(input))
    {
        Console.WriteLine("Title không được để trống.");
        continue;
    }

    try
    {
        var response = await httpClient.PostAsJsonAsync(
            "api/repairs",
            new { title = input.Trim() });

        if (response.IsSuccessStatusCode)
        {
            var created = await response.Content.ReadFromJsonAsync<RepairItem>();
            Console.WriteLine(created is null
                ? "Tạo yêu cầu thành công."
                : $"Tạo thành công: ID {created.Id} - {created.Title}");
        }
        else
        {
            var error = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"Lỗi {(int)response.StatusCode}: {error}");
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Không gọi được API: {ex.Message}");
    }
}

record DeletedRepair(int Id);
