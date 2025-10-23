window.threeInterop = {
    scene: null,
    camera: null,
    renderer: null,
    controls: null,
    mesh: null,

    loadScene: function (canvasId, base64Data) {
        const canvas = document.getElementById(canvasId);
        if (!canvas) {
            console.error("Canvas element not found:", canvasId);
            return;
        }

        // Initialize scene, camera, renderer, controls only once
        if (!this.scene) {
            this.scene = new THREE.Scene();
            this.camera = new THREE.PerspectiveCamera(75, window.innerWidth / window.innerHeight, 0.1, 1000);
            this.renderer = new THREE.WebGLRenderer({ antialias: true, canvas: canvas, depth: true});
            this.renderer.setSize(window.innerWidth, window.innerHeight);

            const light1 = new THREE.DirectionalLight(0xffffff, 0.8);
            light1.position.set(1, 1, 1);
            this.scene.add(light1);
            this.scene.add(new THREE.AmbientLight(0x404040));

            this.controls = new THREE.OrbitControls(this.camera, this.renderer.domElement);

            const animate = () => {
                requestAnimationFrame(animate);
                this.renderer.render(this.scene, this.camera);
            };
            animate();
        }

        // Base64 → ArrayBuffer
        function base64ToArrayBuffer(base64) {
            const byteCharacters = atob(base64);
            const byteNumbers = new Array(byteCharacters.length);
            for (let i = 0; i < byteCharacters.length; i++) {
                byteNumbers[i] = byteCharacters.charCodeAt(i);
            }
            return new Uint8Array(byteNumbers).buffer;
        }

        const arrayBuffer = base64ToArrayBuffer(base64Data);
        const loader = new THREE.STLLoader();
        const geometry = loader.parse(arrayBuffer);

        const material = new THREE.MeshPhongMaterial({
            color: 0x156289,
            specular: 0x111111,
            shininess: 100,
            side: THREE.DoubleSide
        });
        
        // If a mesh exists, replace its geometry and material; otherwise create it
        if (this.mesh) {
            this.mesh.geometry.dispose();
            this.mesh.geometry = geometry;
            this.mesh.material.dispose();
            this.mesh.material = material;
        } else {
            this.mesh = new THREE.Mesh(geometry, material);
            this.scene.add(this.mesh);
        }

        // Center the geometry
        geometry.computeBoundingBox();
        geometry.computeBoundingSphere();
        const center = geometry.boundingSphere.center;
        this.mesh.position.set(-center.x, -center.y, -center.z);

        // Camera positioning
        const radius = geometry.boundingSphere.radius;
        this.camera.position.set(0, 0, radius * 2);
        this.controls.update();
    }
};
