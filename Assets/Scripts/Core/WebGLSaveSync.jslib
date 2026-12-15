mergeInto(LibraryManager.library, {
    SyncPlayerSave: function(callback) {
        FS.syncfs(false, function(error) {
            if (error) console.error("Save synchronization failed:", error);
            {{{ makeDynCall('vi', 'callback') }}}(error ? 1 : 0);
        });
    }
});
