namespace CLI.UI.ManagePosts;

public class ManagePostsView
{
    private readonly CreatePostView createPostView;
    private readonly ListPostsView listPostsView;
    private readonly SinglePostView singlePostView;

    public ManagePostsView(CreatePostView createPostView, ListPostsView listPostsView, SinglePostView singlePostView)
    {
        this.createPostView = createPostView;
        this.listPostsView = listPostsView;
        this.singlePostView = singlePostView;
    }

    public async Task CreatePostAsync()
    {
        await createPostView.ShowAsync();
    }

    public void ListPosts()
    {
        listPostsView.ShowList();
    }

    public async Task ShowSinglePostAsync()
    {
        await singlePostView.ShowAsync();
    }
}
