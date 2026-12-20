#!/usr/bin/env bash
set -euo pipefail

PKG_NAME="sinif-carpim-tablosu-oyunu"
PKG_VERSION="2.0.0"
ARCH="all"
STAGE_DIR="$(mktemp -d)"
BUILD_ROOT="${STAGE_DIR}/${PKG_NAME}_${PKG_VERSION}_${ARCH}"
trap 'rm -rf "${STAGE_DIR}"' EXIT

echo "==> ${PKG_NAME} (${PKG_VERSION}) .deb paketi hazırlanıyor..."

mkdir -p dist
mkdir -p "${BUILD_ROOT}/DEBIAN"
mkdir -p "${BUILD_ROOT}/usr/bin"
mkdir -p "${BUILD_ROOT}/usr/share/${PKG_NAME}"
mkdir -p "${BUILD_ROOT}/usr/share/applications"
mkdir -p "${BUILD_ROOT}/usr/share/icons/hicolor/128x128/apps"
mkdir -p "${BUILD_ROOT}/usr/share/pixmaps"

# DEBIAN/control
cat > "${BUILD_ROOT}/DEBIAN/control" <<EOF
Package: ${PKG_NAME}
Version: ${PKG_VERSION}
Section: education
Priority: optional
Architecture: ${ARCH}
Maintainer: halilsaygin <hllsygn357@hotmail.com>
Homepage: https://github.com/halilsaygin/${PKG_NAME}
Depends: python3 (>= 3.9), python3-gi, python3-gi-cairo, gir1.2-gtk-4.0, gir1.2-gstreamer-1.0, libgtk-4-media-gstreamer | pulseaudio-utils | alsa-utils
Description: Sınıf Çarpım Tablosu Oyunu
 Öğrencilerin çarpım tablosunda pratik yapmasını ve eksikliklerini gidermesini
 sağlayan, Pardus ETAP (Etkileşimli Tahta) ve Linux masaüstü uyumlu PyGTK4
 eğitim uygulaması.
EOF

cp debian/postinst "${BUILD_ROOT}/DEBIAN/postinst"
cp debian/postrm "${BUILD_ROOT}/DEBIAN/postrm"
chmod 755 "${BUILD_ROOT}/DEBIAN/postinst" "${BUILD_ROOT}/DEBIAN/postrm"

# Uygulama dosyaları
cp main.py "${BUILD_ROOT}/usr/share/${PKG_NAME}/"
cp -r data ui utils Resources "${BUILD_ROOT}/usr/share/${PKG_NAME}/"
find "${BUILD_ROOT}/usr/share/${PKG_NAME}" -name "__pycache__" -type d -exec rm -rf {} +

# Başlatıcı betik
cp packaging/${PKG_NAME} "${BUILD_ROOT}/usr/bin/${PKG_NAME}"
chmod 755 "${BUILD_ROOT}/usr/bin/${PKG_NAME}"

# Masaüstü ve ikon dosyaları
cp ${PKG_NAME}.desktop "${BUILD_ROOT}/usr/share/applications/${PKG_NAME}.desktop"
cp Resources/icon_app.png "${BUILD_ROOT}/usr/share/icons/hicolor/128x128/apps/${PKG_NAME}.png"
cp Resources/icon_app.png "${BUILD_ROOT}/usr/share/pixmaps/${PKG_NAME}.png"

# izinleri normalize et ve .deb oluştur
find "${BUILD_ROOT}" -type d -exec chmod 755 {} +
find "${BUILD_ROOT}" -type f -exec chmod 644 {} +
chmod 755 "${BUILD_ROOT}/DEBIAN/postinst" "${BUILD_ROOT}/DEBIAN/postrm" "${BUILD_ROOT}/usr/bin/${PKG_NAME}" "${BUILD_ROOT}/usr/share/${PKG_NAME}/main.py"

dpkg-deb --root-owner-group --build "${BUILD_ROOT}" "dist/${PKG_NAME}_${PKG_VERSION}_${ARCH}.deb"
echo "==> Paket başarıyla oluşturuldu: dist/${PKG_NAME}_${PKG_VERSION}_${ARCH}.deb"
