namespace Service.Auth.Contracts;

public record RefreshTokenRequest(
   string accessToken,
   string refreshToken
);

public record RefreshTokenService(
   string accessToken,
   string refreshToken,
   string ipAddress
);

public record RefreshTokenResult(
   string accessTokenPermission,
   string refreshToken,
   string newAccessToken
);