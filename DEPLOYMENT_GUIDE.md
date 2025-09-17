# Payment Terminal - Deployment Guide

## Pre-Deployment Checklist

### 1. Environment Requirements

- **Operating System**: Windows 7/8/10/11 or Windows Server 2008 R2 or later
- **.NET Framework**: Version 4.6.1 or later
- **Database**: SQL Server 2008 R2 or later
- **Network**: Access to Authorize.Net payment gateway
- **Permissions**: Local administrator rights for installation

### 2. Database Setup

1. **Create Database**:
   ```sql
   CREATE DATABASE PaymentDB;
   ```

2. **Run Setup Script**:
   - Execute `DatabaseSetup.sql` to create required tables
   - Verify all tables and indexes are created successfully

3. **Create Database User**:
   ```sql
   CREATE LOGIN [PaymentTerminalUser] WITH PASSWORD = 'YourSecurePassword';
   USE PaymentDB;
   CREATE USER [PaymentTerminalUser] FOR LOGIN [PaymentTerminalUser];
   GRANT SELECT, INSERT, UPDATE, DELETE ON SCHEMA::dbo TO [PaymentTerminalUser];
   ```

### 3. Configuration Setup

1. **Copy Configuration Template**:
   ```cmd
   copy app.config.template app.config
   ```

2. **Update app.config** with your specific values:

   #### Database Connection
   ```xml
   <add name="PaymentDB" connectionString="server=YOUR_SERVER;uid=PaymentTerminalUser;pwd=YourSecurePassword;database=PaymentDB;Min Pool Size=6;Max Pool Size=10" providerName="System.Data.SqlClient" />
   ```

   #### Authorize.Net Credentials
   ```xml
   <add key="AuthorizeNetLogin" value="YourAuthorizeNetLoginID" />
   <add key="AuthorizeNetPassword" value="YourAuthorizeNetTransactionKey" />
   ```

   #### Encryption Service URLs
   ```xml
   <add key="GenerateKey" value="http://your-server/EncryptionService/service.asmx/GenerateKey"/>
   <add key="AESEncryption" value="http://your-server/EncryptionService/service.asmx/AESEncryption"/>
   <add key="AESDecryption" value="http://your-server/EncryptionService/service.asmx/AESDecryption"/>
   ```

### 4. Encryption Service Setup

The application requires an external encryption service. You have two options:

#### Option A: Use Existing Service
- Update URLs in app.config to point to your existing encryption service
- Ensure the service supports the required endpoints:
  - `/GenerateKey` - Generate new encryption keys
  - `/AESEncryption` - Encrypt data using AES-256
  - `/AESDecryption` - Decrypt data using AES-256

#### Option B: Deploy Custom Service
- Create a web service with the required encryption endpoints
- Ensure it supports the same parameter format as expected by the application
- Deploy to a secure server with HTTPS enabled

### 5. File System Setup

1. **Create Log Directory**:
   ```cmd
   mkdir C:\Logs
   icacls C:\Logs /grant "Users:(OI)(CI)F"
   ```

2. **Create Application Directory**:
   ```cmd
   mkdir C:\PaymentTerminal
   ```

### 6. Security Configuration

1. **Firewall Rules**:
   - Allow outbound HTTPS (443) for Authorize.Net communication
   - Allow outbound HTTP/HTTPS for encryption service communication
   - Allow inbound connections to database (if remote)

2. **Windows Security**:
   - Run application with minimal required permissions
   - Consider using Windows Service account for production
   - Enable Windows Event Logging for audit purposes

## Deployment Steps

### 1. Build Application

1. Open solution in Visual Studio
2. Update all placeholder values in code
3. Build in Release mode
4. Run tests to verify functionality

### 2. Deploy Files

1. **Copy Application Files**:
   ```cmd
   xcopy "bin\Release\*" "C:\PaymentTerminal\" /E /I
   ```

2. **Copy Configuration**:
   ```cmd
   copy app.config "C:\PaymentTerminal\"
   ```

3. **Set Permissions**:
   ```cmd
   icacls "C:\PaymentTerminal" /grant "Users:(OI)(CI)RX"
   ```

### 3. Initial Configuration

1. **Generate Encryption Keys**:
   - Run the application
   - Access Key Management from the menu
   - Generate a new encryption key
   - Set a strong password for the key
   - Activate the key

2. **Test Database Connection**:
   - Verify application can connect to database
   - Check that all required tables exist

3. **Test Authorize.Net Connection**:
   - Use test mode first
   - Process a test transaction
   - Verify response codes and logging

### 4. Production Configuration

1. **Switch to Production Mode**:
   - Update Authorize.Net credentials to production values
   - Change Authorize.Net URL to production endpoint
   - Disable test mode in application

2. **Security Hardening**:
   - Remove debug logging
   - Secure log file permissions
   - Enable Windows Event Log integration

3. **Performance Tuning**:
   - Adjust database connection pool settings
   - Configure appropriate log levels
   - Set up log rotation

## Post-Deployment Verification

### 1. Functional Testing

- [ ] Application starts without errors
- [ ] Database connection successful
- [ ] Key management functions work
- [ ] Test payment processing works
- [ ] Transaction lookup functions work
- [ ] Logging is working correctly

### 2. Security Testing

- [ ] No credentials visible in logs
- [ ] Credit card data is properly encrypted
- [ ] Database access is properly restricted
- [ ] Network communication is secure

### 3. Performance Testing

- [ ] Application responds within acceptable time limits
- [ ] Database queries perform well
- [ ] Memory usage is reasonable
- [ ] No memory leaks detected

## Maintenance

### Regular Tasks

1. **Log Monitoring**:
   - Review application logs daily
   - Monitor for errors or security issues
   - Archive old log files

2. **Key Rotation**:
   - Generate new encryption keys periodically
   - Update existing encrypted data with new keys
   - Archive old keys securely

3. **Database Maintenance**:
   - Regular database backups
   - Monitor database performance
   - Clean up old transaction data as needed

### Troubleshooting

#### Common Issues

1. **Database Connection Errors**:
   - Verify connection string
   - Check database server status
   - Verify user permissions

2. **Authorize.Net Errors**:
   - Verify credentials
   - Check network connectivity
   - Review Authorize.Net account status

3. **Encryption Service Errors**:
   - Verify service URLs
   - Check service availability
   - Review service logs

#### Log Locations

- Application Log: `C:\Logs\CCT.log`
- Key Management Log: `C:\Logs\CCT_key.log`
- Windows Event Log: Application and System logs

## Support and Updates

- Keep Authorize.Net SDK updated
- Monitor for security updates
- Review and update encryption methods as needed
- Maintain backup and recovery procedures

## Compliance Notes

- Ensure PCI DSS compliance for credit card handling
- Implement proper audit trails
- Maintain data retention policies
- Regular security assessments recommended
