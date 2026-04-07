namespace wpf_ui_template.Services;

public sealed class TodoEditorState : ITodoEditorState
{
    public Guid? EditableTodoId { get; set; }
}
