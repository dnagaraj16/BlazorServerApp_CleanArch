## create a program to calculate the area of a circle given its radius
import math

def calculate_circle_area(radius):
    area = math.pi * radius ** 2
    return area
# Get user input for the radius
radius_input = float(input("Enter the radius of the circle: "))
# Calculate the area    
area = calculate_circle_area(radius_input)
# Print the result 
print(f"The area of the circle with radius {radius_input} is: {area:.2f}")
