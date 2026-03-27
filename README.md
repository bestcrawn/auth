# DotNetAuthAPI — JWT Authentication Örnek Projesi

ASP.NET Core 8 Web API ile JWT tabanlı kimlik doğrulama örneği.

## Özellikler

| Endpoint | Method | Auth | Açıklama |
|---|---|---|---|
| `/api/auth/register` | POST | - | Yeni kullanıcı kaydı |
| `/api/auth/login` | POST | - | Giriş → JWT token |
| `/api/auth/profile` | GET | Bearer | Oturum açmış kullanıcı bilgisi |
| `/api/auth/admin/users` | GET | Bearer + Admin | Tüm kullanıcıları listele |

## Hızlı Başlangıç

```bash
dotnet run
# Swagger: https://localhost:{PORT}/swagger
```

## Kullanım Akışı

1. **Register** → `POST /api/auth/register` body'ye `{ username, email, password }` gönder
2. **Login** → `POST /api/auth/login` → `token` al
3. Swagger'da **Authorize** butonuna tıkla → `Bearer {token}` gir
4. `/api/auth/profile` ile profil bilgini gör

## Yapı

```
DotNetAuthAPI/
├── Controllers/
│   └── AuthController.cs     # Register, Login, Profile, AdminUsers
├── DTOs/
│   └── AuthDtos.cs           # Request/Response modelleri
├── Models/
│   └── User.cs               # Kullanıcı entity
├── Services/
│   ├── TokenService.cs       # JWT üretimi
│   └── UserService.cs        # In-memory kullanıcı store
├── appsettings.json          # JWT config
└── Program.cs                # Uygulama bootstrap + middleware
```

## Notlar

- Şifre hashleme için **BCrypt** kullanılır
- Kullanıcılar bellekte tutulur (uygulama yeniden başlayınca sıfırlanır)
- Gerçek projede `UserService` yerine **EF Core + DbContext** kullanın
- `appsettings.json`'daki JWT key'ini production'da **environment variable** ile override edin
