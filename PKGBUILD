     1	# Maintainer: Psintel <psintel@users.noreply.github.com>
     2	_pkgname=renamer
     3	pkgname=${_pkgname}-bin
     4	pkgver=1.0.0
     5	pkgrel=1
     6	pkgdesc="Cross-platform desktop bulk file renamer built with .NET and Avalonia UI"
     7	arch=('x86_64')
     8	url="https://github.com/Psintel/Renamer"
     9	license=('MIT')
    10	depends=('glibc' 'icu' 'fontconfig' 'libx11' 'mesa')
    12	makedepends=()
    13	optdepends=('xdg-user-dirs: open containing folder from the app')
    14	source=("${_pkgname}-${pkgver}.tar.gz::${url}/releases/download/v${pkgver}/Renamer-linux-x64.tar.gz")
    15	sha256sums=("54d07539bab119f0885781d8e5d585f0fa8ea9ed61d028d1333c450ec8fae3ea")
    16	
    17	prepare() {
    18	    # The tarball contains a single self-contained binary named "Renamer.App".
    19	    mv Renamer.App renamer
    20	}
    21	
    22	build() {
    23	    # Pre-generate the icon so package() stays offline-safe.
    24	    cat > renamer.svg <<'EOF'
    25	<svg xmlns="http://www.w3.org/2000/svg" width="256" height="256" viewBox="0 0 256 256">
    26	  <rect x="16" y="16" width="224" height="224" rx="36" fill="#1c6ea4"/>
    27	  <text x="128" y="172" font-family="sans-serif" font-size="140" font-weight="bold"
    28	        text-anchor="middle" fill="#ffffff">R</text>
    29	</svg>
    30	EOF
    31	}
    32	
    33	package() {
    34	    install -Dm755 renamer "${pkgdir}/usr/lib/${_pkgname}/renamer"
    35	    ln -s "/usr/lib/${_pkgname}/renamer" "${pkgdir}/usr/bin/renamer"
    36	
    37	    install -Dm644 renamer.svg "${pkgdir}/usr/share/icons/hicolor/scalable/apps/${_pkgname}.svg"
    38	
    39	    cat > "${pkgdir}/usr/share/applications/${_pkgname}.desktop" <<EOF
    40	[Desktop Entry]
    41	Type=Application
    42	Name=Renamer
    43	GenericName=Bulk File Renamer
    44	Comment=Rename files in bulk with a rule pipeline and live preview
    45	Exec=renamer
    46	Icon=${_pkgname}
    47	Terminal=false
    48	Categories=Utility;FileTools;
    49	StartupWMClass=Renamer.App
    50	EOF
    51	
    52	    # The release tarball contains only the binary; ship the MIT text inline.
    53	    install -dm755 "${pkgdir}/usr/share/licenses/${pkgname}"
    54	    cat > "${pkgdir}/usr/share/licenses/${pkgname}/LICENSE" <<'EOF'
    55	MIT License
    56	
    57	Copyright (c) Psintel
    58	
    59	Permission is hereby granted, free of charge, to any person obtaining a copy
    60	of this software and associated documentation files (the "Software"), to deal
    61	in the Software without restriction, including without limitation the rights
    62	to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
    63	copies of the Software, and to permit persons to whom the Software is
    64	furnished to do so, subject to the following conditions:
    65	
    66	The above copyright notice and this permission notice shall be included in all
    67	copies or substantial portions of the Software.
    68	
    69	THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
    70	IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
    71	FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
    72	AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
    73	LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
    74	OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
    75	SOFTWARE.
    76	EOF
    77	}
    78	
