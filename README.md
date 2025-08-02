# Code First Veritabanı İlişkisi

Bu proje, Entity Framework Core kullanarak **Code First** yaklaşımıyla oluşturulmuş basit bir ASP.NET Core projesidir. Temel amacı, bir-çok (one-to-many) ilişkisine sahip iki tabloyu (User ve Post) kod üzerinden veritabanına yansıtmaktır.

## Proje Hakkında

Bu projenin temel odak noktası, bir kullanıcıya ait birden fazla gönderinin olabileceği, ancak her gönderinin yalnızca bir kullanıcıya ait olduğu bir senaryoyu modellemektir.

* **Kullanıcılar (`Users`)**:
    * Birincil anahtara (`Id`) sahiptir.
    * `Username` ve `Email` gibi bilgileri içerir.
* **Gönderiler (`Posts`)**:
    * Birincil anahtara (`Id`) sahiptir.
    * `Title` ve `Content` gibi gönderi bilgilerini içerir.
    * Hangi kullanıcıya ait olduğunu belirten bir yabancı anahtar (`UserId`) içerir.
### VeriTabani Gorselleri
<img width="1449" height="859" alt="image" src="https://github.com/user-attachments/assets/8dff9b06-25f7-4250-ab72-82d758195c90" />
<img width="1449" height="859" alt="image" src="https://github.com/user-attachments/assets/50cddf33-0231-4127-a553-a3e4236aeb22" />
