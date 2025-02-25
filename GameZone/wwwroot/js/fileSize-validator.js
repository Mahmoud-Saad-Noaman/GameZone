$.validator.addMethod('filesize', function (value, element, param) {
    return this.optional(element) || element.file[0].size <= param;
}); 