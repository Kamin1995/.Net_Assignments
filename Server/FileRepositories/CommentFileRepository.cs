using System.IO;
using System.Text.Json;
using Entities;
using RepositoryContracts;

namespace FileRepositories;

public class CommentFileRepository : ICommentRepository
{
    private readonly string filePath = "comments.json";

    public CommentFileRepository()
    {
        if (!File.Exists(filePath))
        {
            File.WriteAllText(filePath, "[]");
        }
    }

    private async Task<List<Comment>> LoadAsync()
    {
        string commentsAsJson = await File.ReadAllTextAsync(filePath);
        return JsonSerializer.Deserialize<List<Comment>>(commentsAsJson)!;
    }

    private async Task SaveAsync(List<Comment> comments)
    {
        string commentsAsJson = JsonSerializer.Serialize(comments);
        await File.WriteAllTextAsync(filePath, commentsAsJson);
    }

    public async Task<Comment> AddAsync(Comment comment)
    {
        List<Comment> comments = await LoadAsync();
        int maxId = comments.Count > 0 ? comments.Max(c => c.CommentId) : 0;
        comment.CommentId = maxId + 1;

        comments.Add(comment);
        await SaveAsync(comments);

        return comment;
    }

    public async Task DeleteAsync(int id)
    {
        List<Comment> comments = await LoadAsync();
        Comment? toRemove = comments.SingleOrDefault(c => c.CommentId == id);

        if (toRemove is null)
            throw new InvalidOperationException($"Comment with ID {id} not found");

        comments.Remove(toRemove);
        await SaveAsync(comments);
    }

    public IQueryable<Comment> GetMany()
    {
        string commentsAsJson = File.ReadAllTextAsync(filePath).Result;
        List<Comment> comments = JsonSerializer.Deserialize<List<Comment>>(commentsAsJson)!;
        return comments.AsQueryable();
    }

    public async Task<Comment> GetSingleAsync(int id)
    {
        List<Comment> comments = await LoadAsync();
        Comment? comment = comments.SingleOrDefault(c => c.CommentId == id);

        if (comment is null)
            throw new InvalidOperationException($"Comment with ID {id} not found");

        return comment;
    }

    public async Task UpdateAsync(Comment comment)
    {
        List<Comment> comments = await LoadAsync();
        Comment? existing = comments.SingleOrDefault(c => c.CommentId == comment.CommentId);

        if (existing is null)
            throw new InvalidOperationException($"Comment with ID {comment.CommentId} not found");

        comments.Remove(existing);
        comments.Add(comment);

        await SaveAsync(comments);
    }
}