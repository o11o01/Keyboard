import createOpenSCADModule from '/openscad/openscad.wasm.js';
window.OpenSCADInterop = {
    async compile(scadCode) {
        // Create a fresh module instance each compile
        const module = await createOpenSCADModule({
            noInitialRun: true,
            locateFile: path => `/openscad/${path}`
        });

        const scadFile = "/input.scad";
        const outputFile = "/output.stl";

        module.FS.writeFile(scadFile, scadCode);

        try {
            module.callMain([scadFile, "-o", outputFile]);
        } catch (e) {
            console.error("OpenSCAD compile failed:", e);
            throw e;
        }

        const result = module.FS.readFile(outputFile);

        // Convert safely to base64
        let binary = new Uint8Array(result);
        let chunkSize = 0x8000;
        let resultStr = '';
        for (let i = 0; i < binary.length; i += chunkSize) {
            let chunk = binary.subarray(i, i + chunkSize);
            resultStr += String.fromCharCode.apply(null, chunk);
        }
        return btoa(resultStr);
    }
};
