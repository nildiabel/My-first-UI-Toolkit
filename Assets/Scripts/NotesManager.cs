using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class NotesManager : MonoBehaviour
{
    [SerializeField] private UIDocument uiDocument;
    [SerializeField] private VisualTreeAsset noteTemplate; // Opcional: Si quisieras un diseño complejo para cada nota

    // Referencias a los elementos de la UI
    private TextField _inputTitle;
    private TextField _inputContent;
    private Button _btnAdd;
    private VisualElement _notesListContainer;
    private VisualElement _notePreviewContainer;

    // Clase simple para guardar los datos
    private class NoteData
    {
        public string Title;
        public string Content;
    }

    private List<NoteData> _allNotes = new List<NoteData>();

    private void OnEnable()
    {
        // 1. Obtener el elemento raíz
        var root = uiDocument.rootVisualElement;

        // 2. Buscar los elementos por su nombre (ID en UI Builder)
        _inputTitle = root.Q<TextField>("InputTitle");
        _inputContent = root.Q<TextField>("InputContent");
        _btnAdd = root.Q<Button>("BtnAdd");
        
        _notesListContainer = root.Q<VisualElement>("NotesList");
        _notePreviewContainer = root.Q<VisualElement>("NotePreview");

        // 3. Conectar el botón
        if (_btnAdd != null)
            _btnAdd.clicked += OnAddNoteClicked;
    }

    private void OnAddNoteClicked()
    {
        // Validar que no esté vacío
        if (string.IsNullOrEmpty(_inputTitle.value) || string.IsNullOrEmpty(_inputContent.value))
        {
            Debug.LogWarning("Por favor escribe un título y contenido.");
            return;
        }

        // 1. Crear los datos de la nota
        NoteData newNote = new NoteData
        {
            Title = _inputTitle.value,
            Content = _inputContent.value
        };

        _allNotes.Add(newNote);

        // 2. Crear el elemento visual para la lista (La "Ficha" en la columna izquierda)
        Button noteButton = new Button();
        noteButton.text = newNote.Title;
        noteButton.AddToClassList("note-list-item"); // Para estilarlo luego en USS
        
        // Estilos básicos por código (mejor mover esto a USS)
        noteButton.style.height = 40;
        noteButton.style.marginBottom = 5;
        noteButton.style.unityTextAlign = TextAnchor.MiddleLeft;

        // 3. Acción al hacer clic en esta nota específica
        noteButton.clicked += () => DisplayNotePreview(newNote);

        // 4. Añadir a la lista visual
        _notesListContainer.Add(noteButton);

        // 5. Limpiar los inputs
        _inputTitle.value = "";
        _inputContent.value = "";
    }

    private void DisplayNotePreview(NoteData note)
    {
        // Limpiar el contenedor de vista previa anterior
        _notePreviewContainer.Clear();

        // Crear Título Grande
        Label titleLabel = new Label(note.Title);
        titleLabel.style.fontSize = 24;
        titleLabel.style.unityFontStyleAndWeight = FontStyle.Bold;
        titleLabel.style.marginBottom = 10;
        titleLabel.style.whiteSpace = WhiteSpace.Normal; // Permitir salto de línea

        // Crear Contenido
        Label contentLabel = new Label(note.Content);
        contentLabel.style.fontSize = 16;
        contentLabel.style.whiteSpace = WhiteSpace.Normal;

        // Añadir al panel derecho
        _notePreviewContainer.Add(titleLabel);
        _notePreviewContainer.Add(contentLabel);
    }
}