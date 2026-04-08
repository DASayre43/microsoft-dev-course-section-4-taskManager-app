window.taskStorage = {
    get: function () {
        return localStorage.getItem("tasks");
    },
    set: function (tasksJson) {
        localStorage.setItem("tasks", tasksJson);
    }
};