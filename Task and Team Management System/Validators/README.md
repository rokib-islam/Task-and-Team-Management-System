# FluentValidation Implementation

This project uses FluentValidation for comprehensive request validation. FluentValidation provides a fluent interface for building strongly-typed validation rules.

## Features

- **Selective Validation**: Validation is applied only to create and update operations
- **Rich Validation Rules**: Comprehensive validation rules for all request DTOs
- **Custom Error Messages**: User-friendly error messages for validation failures
- **Integration with Logging**: Validation errors are logged using the centralized logging system

## Validation Rules

### LoginRequest
- Email: Required, valid email format, max 100 characters
- Password: Required, min 6 characters, max 100 characters

### CreateUserRequest
- FullName: Required, 2-100 characters, letters and spaces only
- Email: Required, valid email format, max 100 characters
- Password: Required, 8-100 characters, must contain uppercase, lowercase, number, and special character
- Role: Required, valid enum value, cannot be Admin

### UpdateUserRequest
- Id: Required, greater than 0
- FullName: Required, 2-100 characters, letters and spaces only
- Email: Required, valid email format, max 100 characters
- Role: Required, valid enum value

### CreateTaskRequest
- Title: Required, 3-200 characters
- Description: Required, 10-1000 characters
- Status: Required, valid enum value, cannot be Completed
- AssignedToId: Optional, greater than 0 if provided
- TeamId: Optional, greater than 0 if provided
- DueDate: Optional, must be in the future if provided

### CreateTeamRequest
- Name: Required, 2-100 characters, alphanumeric, spaces, hyphens, underscores
- Description: Required, 10-500 characters

### AddTeamMemberRequest
- TeamId: Required, greater than 0
- UserId: Required, greater than 0
- Role: Required, max 50 characters

### PaginationRequest
- PageNumber: Required, 1-1000
- PageSize: Required, 1-100
- SearchTerm: Optional, max 200 characters
- SortBy: Optional, max 50 characters
- SortOrder: Optional, valid enum value

## Usage

### 1. Selective Validation
FluentValidation validates only create and update requests. If validation fails, it returns a `400 Bad Request` with detailed error messages:

```json
{
  "Message": "Validation failed",
  "Errors": [
    "Email is required",
    "Password must be at least 8 characters long"
  ],
  "Timestamp": "2025-08-24T10:00:00.000Z"
}
```

### 2. Adding New Validators
To add validation for a new request DTO:

1. Create a new validator class:
```csharp
public class MyRequestValidator : AbstractValidator<MyRequest>
{
    public MyRequestValidator()
    {
        RuleFor(x => x.Property)
            .NotEmpty().WithMessage("Property is required")
            .MaximumLength(100).WithMessage("Property cannot exceed 100 characters");
    }
}
```

2. Use the validator in your controller's create/update methods:
```csharp
[HttpPost]
public async Task<IActionResult> Create([FromBody] MyRequest request)
{
    var validator = new MyRequestValidator();
    var validationResult = await validator.ValidateAsync(request);
    
    if (!validationResult.IsValid)
    {
        var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
        return BadRequest(new { message = "Validation failed", errors });
    }
    
    // Your logic here
}
```

### 3. Custom Validation Rules
You can create custom validation rules:

```csharp
RuleFor(x => x.Email)
    .MustAsync(async (email, cancellation) =>
    {
        // Custom async validation logic
        return !await IsEmailAlreadyTaken(email);
    })
    .WithMessage("Email is already taken");
```

### 4. Conditional Validation
Use conditional validation with `.When()`:

```csharp
RuleFor(x => x.ConfirmPassword)
    .Equal(x => x.Password)
    .When(x => !string.IsNullOrEmpty(x.Password))
    .WithMessage("Passwords must match");
```

## Error Handling

Validation errors are automatically handled by the global error handling middleware and logged using the centralized logging system. This ensures:

- Consistent error responses across the API
- Proper logging of validation failures
- User-friendly error messages
- Centralized error handling

## Benefits

1. **Type Safety**: Strongly-typed validation rules
2. **Maintainability**: Easy to modify and extend validation rules
3. **Performance**: Validation only happens when needed (create/update operations)
4. **Consistency**: Uniform validation across create and update endpoints
5. **User Experience**: Clear, actionable error messages
6. **Logging Integration**: All validation failures are logged for monitoring
7. **Flexibility**: Read operations (GET) are not slowed down by validation
