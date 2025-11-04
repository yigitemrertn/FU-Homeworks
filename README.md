# OpenCvApp

Görüntüde Nesne Algılama Uygulaması (Object Detection App)

Kısa Açıklama
- `OpenCvApp` bir C# Windows Forms uygulamasıdır. OpenCvSharp ve DNN (Deep Neural Networks) modülü kullanılarak görüntülerde MobileNet SSD (Caffe) ile nesne algılama gerçekleştirir.
- Örnek dosyalar: `Program.cs`, `Form1.cs`, `Form1.Designer.cs`.

Özellikler
- Platform: .NET Framework 4.7.2 (C# 7.3)
- UI: Windows Forms
- Görüntü işleme: `OpenCvSharp` (OpenCvSharp4, OpenCvSharp4.runtime.win, OpenCvSharp4.Extensions)
- Model: MobileNet SSD (Caffe) — gerçek zamanlı olmayan resim bazlı algılama
- Çıkış: Algılanan nesneler için sınırlayıcı kutu (bounding box) ve etiket; en yüksek güven skorlu nesne `lblResult` içinde gösterilir

Gereksinimler
- __Visual Studio 2026__ (veya uyumlu bir Visual Studio sürümü)
- .NET Framework 4.7.2 hedefi
- NuGet paketleri:
  - `OpenCvSharp4`
  - `OpenCvSharp4.runtime.win`
  - `OpenCvSharp4.Extensions`

Model Dosyaları
- Aşağıdaki iki dosya uygulamanın çalıştırılabilir dizininde (`bin\Debug` veya `bin\Release`) bulunmalıdır:
  - `MobileNetSSD_deploy.caffemodel`
  - `MobileNetSSD_deploy.prototxt`
- Bu dosyaları internetten indirip proje köküne veya doğrudan çıkış dizinine koyabilirsiniz. (Alternatif: Solution Explorer içinde dosyaya sağ tıklayıp dosya özelliklerinden `__Copy to Output Directory__` değerini `__Copy if newer__` veya `__Copy always__` olarak ayarlayın.)

Kurulum & Hızlı Başlatma
1. Depoyu klonlayın:
   - `git clone https://github.com/yigitemrertn/OpenCvApp.git`
2. Çözümü açın:
   - Çözümü __Visual Studio 2026__ ile açın.
3. NuGet paketlerini geri yükleyin:
   - __Build > Restore NuGet Packages__ veya Solution üzerinde sağ tıklayıp `Restore`.
4. Model dosyalarını `bin\Debug` veya proje köküne yerleştirin (veya `__Copy to Output Directory__` ayarını yapın).
5. Derleyin ve çalıştırın:
   - __Build > Build Solution__ ardından __Debug > Start Debugging__.

Kullanım
- Uygulamayı çalıştırın.
- `Upload Photo` (Fotoğraf Yükle) butonuna tıklayın.
- JPG/PNG/BMP formatında bir resim seçin.
- Resim `PictureBox` içinde gösterilir ve otomatik olarak nesne algılama çalışır.
- Algılanan nesneler üzerinde yeşil kutu ve etiket görünür; en güvenilir sonuç `lblResult` etiketinde gösterilir.

Dosya Yapısı (Önemli)
- `Program.cs` — uygulama başlangıç noktası
- `Form1.cs` / `Form1.Designer.cs` — UI ve uygulama mantığı
- `MobileNetSSD_deploy.caffemodel`, `MobileNetSSD_deploy.prototxt` — model dosyaları (harici)
- `OpenCvApp.csproj` — proje ayarları ve referanslar

Sık Karşılaşılan Sorunlar
- Model dosyaları bulunamıyor: `MobileNetSSD_deploy.*` dosyalarının çıkış dizininde olduğundan emin olun.
- Native DLL hataları / OpenCV runtime eksik: `OpenCvSharp4.runtime.win` paketinin yüklü ve restore edilmiş olduğundan emin olun.
- Hatalı NuGet referansları: Çözümü açtıktan sonra __Build > Restore NuGet Packages__ çalıştırın.

Geliştirme ve Katkı
- Küçük düzeltmeler ve PR'ler kabul edilir. Büyük değişiklikler öncesi issue açın.
- Kod stiline ve mevcut isimlendirmeye sadık kalın; UI değişikliklerini mümkünse Designer üzerinden yapın.

Lisans
- Proje için bir lisans eklenmemiştir. Kullanım/dağıtım kurallarını belirlemek için bir `LICENSE` dosyası ekleyin.

İletişim
- Proje ile ilgili sorun veya öneriler için issue açın.
