namespace CLI.UI.ManageComments;

public class ManageCommentsView
{
    private readonly CreateCommentView createCommentView;
    private readonly ListCommentsView listCommentsView;
    private readonly SingleCommentView singleCommentView;

    public ManageCommentsView(CreateCommentView createCommentView, ListCommentsView listCommentsView, SingleCommentView singleCommentView)
    {
        this.createCommentView = createCommentView;
        this.listCommentsView = listCommentsView;
        this.singleCommentView = singleCommentView;
    }

    public async Task CreateCommentAsync()
    {
        await createCommentView.ShowAsync();
    }

    public void ListComments()
    {
        listCommentsView.ShowList();
    }

    public async Task ShowSingleCommentAsync()
    {
        await singleCommentView.ShowAsync();
    }
}
