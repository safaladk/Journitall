window.quillInterop = {
    editors: {},

    createQuill: function (editorId, dotNetRef) {
        try {
            // First, I need to make sure the Quill library is actually loaded
            if (typeof Quill === 'undefined') {
                console.error('Quill library not loaded yet');
                // Maybe I should notify Blazor here if it fails
                return;
            }

            var container = document.getElementById(editorId);
            if (!container) {
                console.error('Quill container not found:', editorId);
                return;
            }

            var quill = new Quill('#' + editorId, {
                theme: 'snow',
                modules: {
                    toolbar: [
                        [{ 'header': [1, 2, 3, false] }],
                        ['bold', 'italic', 'underline', 'strike'],
                        [{ 'list': 'ordered' }, { 'list': 'bullet' }],
                        [{ 'color': [] }, { 'background': [] }],
                        ['link', 'blockquote', 'code-block'],
                        ['clean']
                    ]
                },
                placeholder: 'Write your journal entry here...'
            });

            this.editors[editorId] = {
                quill: quill,
                dotNetRef: dotNetRef
            };

            // I'll listen for any text changes and push them back to Blazor
            quill.on('text-change', function () {
                var content = quill.root.innerHTML;
                dotNetRef.invokeMethodAsync('OnContentChanged', content);
            });

            console.log('Quill editor created:', editorId);
        } catch (error) {
            console.error('Error creating Quill editor:', error);
        }
    },

    setContent: function (editorId, content) {
        try {
            var editor = this.editors[editorId];
            if (editor && editor.quill) {
                editor.quill.root.innerHTML = content || '';
                console.log('Quill content set:', editorId);
            }
        } catch (error) {
            console.error('Error setting Quill content:', error);
        }
    },

    getContent: function (editorId) {
        try {
            var editor = this.editors[editorId];
            if (editor && editor.quill) {
                return editor.quill.root.innerHTML;
            }
            return '';
        } catch (error) {
            console.error('Error getting Quill content:', error);
            return '';
        }
    },

    destroy: function (editorId) {
        try {
            var editor = this.editors[editorId];
            if (editor && editor.quill) {
                delete this.editors[editorId];
                console.log('Quill editor destroyed:', editorId);
            }
        } catch (error) {
            console.error('Error destroying Quill editor:', error);
        }
    }
};

console.log('Quill interop loaded successfully');
