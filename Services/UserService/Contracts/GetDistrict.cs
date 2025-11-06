namespace UserService.Contracts;

public record LocationRequest(double Lat, double Lon);
public record DistrictResponse(string MaQuan, string TenQuan, string Message);
