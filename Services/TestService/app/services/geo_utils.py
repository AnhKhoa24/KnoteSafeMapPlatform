import random
import math


def random_point_nearby(lat: float, lng: float, radius_km: float):
    """
    Random 1 điểm quanh (lat, lng) trong bán kính radius_km
    """
    r = radius_km * math.sqrt(random.random())
    theta = random.random() * 2 * math.pi

    delta_lat = r / 111.32
    delta_lng = r / (111.32 * math.cos(math.radians(lat)))

    new_lat = lat + delta_lat * math.sin(theta)
    new_lng = lng + delta_lng * math.cos(theta)

    return new_lat, new_lng
