     # Maintainer: Psintel <psintel@users.noreply.github.com>
     _pkgname=renamer
     pkgname=${_pkgname}-bin
     pkgver=1.0.0
     pkgrel=1
     pkgdesc="Cross-platform desktop bulk file renamer built with .NET and Avalonia UI"
     arch=('x86_64')
     url="https://github.com/Psintel/Renamer"
 	license=('MIT')
    	depends=('glibc' 'icu' 'fontconfig' 'libx11' 'mesa')
    	makedepends=()
     optdepends=('xdg-user-dirs: open containing folder from the app')
    	source=("${_pkgname}-${pkgver}.tar.gz::${url}/releases/download/v${pkgver}/Renamer-linux-x64.tar.gz")
    	sha256sums=("54d07539bab119f0885781d8e5d585f0fa8ea9ed61d028d1333c450ec8fae3ea")
    	
    	prepare() {
    	    # The tarball contains a single self-contained binary named "Renamer.App".
    	    mv Renamer.App renamer
    	}
    	
    	build() {
    	    # Pre-generate the icon so package() stays offline-safe.
    	    cat > renamer.svg <<'EOF'
    	<svg xmlns="http://www.w3.org/2000/svg" width="256" height="256" viewBox="0 0 256 256">
    	  <rect x="16" y="16" width="224" height="224" rx="36" fill="#1c6ea4"/>
    	  <text x="128" y="172" font-family="sans-serif" font-size="140" font-weight="bold"
    	        text-anchor="middle" fill="#ffffff">R</text>
    	</svg>
    	EOF
    	}
    	
    	package() {
    	    install -Dm755 renamer "${pkgdir}/usr/lib/${_pkgname}/renamer"
    	    ln -s "/usr/lib/${_pkgname}/renamer" "${pkgdir}/usr/bin/renamer"
    	
    	    install -Dm644 renamer.svg "${pkgdir}/usr/share/icons/hicolor/scalable/apps/${_pkgname}.svg"
    	
    	    cat > "${pkgdir}/usr/share/applications/${_pkgname}.desktop" <<EOF
    	[Desktop Entry]
    	Type=Application
    	Name=Renamer
    	GenericName=Bulk File Renamer
    	Comment=Rename files in bulk with a rule pipeline and live preview
    	Exec=renamer
    	Icon=${_pkgname}
    	Terminal=false
    	Categories=Utility;FileTools;
    	StartupWMClass=Renamer.App
    	EOF
    	
    	    # The release tarball contains only the binary; ship the MIT text inline.
    	    install -dm755 "${pkgdir}/usr/share/licenses/${pkgname}"
    	    cat > "${pkgdir}/usr/share/licenses/${pkgname}/LICENSE" <<'EOF'
    	MIT License
    	
    	Copyright (c) Psintel
    	
    	Permission is hereby granted, free of charge, to any person obtaining a copy
    	of this software and associated documentation files (the "Software"), to deal
    	in the Software without restriction, including without limitation the rights
    	to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
    	copies of the Software, and to permit persons to whom the Software is
    	furnished to do so, subject to the following conditions:
    	
    	The above copyright notice and this permission notice shall be included in all
    	copies or substantial portions of the Software.
    	
    	THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
    	IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
    	FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
    	AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
    	LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
    	OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
    	SOFTWARE.
    	EOF
    	}
    	
