# WhatsApp Business API Setup Guide

## Step 1: Apply for WhatsApp Business API Access

### Prerequisites:
- **Facebook Business Account** - Create one at https://business.facebook.com/
- **WhatsApp Business Account** - Linked to your Facebook Business Account
- **Verified Business** - Complete Facebook's business verification process

### Application Process:
1. Go to [Facebook Developers](https://developers.facebook.com/)
2. Create a new app or use existing Business app
3. Add the **WhatsApp** product to your app
4. Complete the application form with:
   - Business details
   - Use case description (educational institution)
   - Phone numbers for testing
5. Wait for Meta's approval (can take 1-4 weeks)

## Step 2: Get API Credentials

Once approved, you'll receive:

### Required Credentials:
- **Access Token** - Permanent token for API authentication
- **Phone Number ID** - Unique identifier for your WhatsApp number
- **Business Account ID** - Your WhatsApp Business Account ID

### Optional but Recommended:
- **Webhook URL** - For receiving message status updates
- **Verify Token** - For webhook verification

## Step 3: Configure Site Settings

In your Academy admin panel:

1. Navigate to **Site Settings** → **Email & WhatsApp** tab
2. Enable WhatsApp: Check **"Is WhatsApp Enabled"**
3. Configure the following fields:

### WhatsApp Configuration:
```
WhatsApp Sender Phone Number: +966501234567
WhatsApp Access Token: EAAxxxxxxxxxx... (from Facebook)
WhatsApp Phone Number ID: 1xxxxxxxxxx... (from Facebook)
WhatsApp API Version: v18.0
WhatsApp Business Account ID: 1xxxxxxxxxx... (from Facebook)
```

## Step 4: Test the Integration

### Using the Admin Panel:
1. Go to **WhatsApp** section in admin menu
2. Use the **"Send Test Message"** form
3. Enter a phone number and message
4. Click **"Send Test"**

### Expected Results:
- Message appears in the messages list
- Status shows as "sent" (green badge)
- No errors in the application logs

## Step 5: Monitor Message Delivery

### Admin Dashboard:
- **WhatsApp → Statistics** - View success rates and message counts
- **WhatsApp → Messages** - See all sent messages with status
- Real-time updates every 30 seconds

### Database Monitoring:
Check the `WhatsappMessages` table for:
- Message status (pending, sent, failed)
- Error details for failed messages
- Delivery timestamps

## Step 6: Production Usage

### Integration Points:
The WhatsApp integration is automatically used in:

1. **Session Reminders** - Before scheduled sessions
2. **Session Reports** - After session completion
3. **Calendar Notifications** - When new schedules are created
4. **Custom Messages** - Via API calls

### Example Usage in Code:
```csharp
// Inject the service
private readonly IMessageService _messageService;

// Send session reminder
await _messageService.SendWhatsAppMessageAsync(
    "+966501234567",
    "مرحبا! تذكير بجلستك القادمة في الرياضيات",
    "SessionReminder",
    siteSettings
);
```

## Troubleshooting

### Common Issues:

#### 1. "Invalid parameter" Error
- **Cause**: Incorrect phone number format
- **Solution**: Ensure phone numbers start with + and country code

#### 2. "Access token expired" Error
- **Cause**: Token expired or invalid
- **Solution**: Regenerate token in Facebook Developers

#### 3. "Rate limit exceeded" Error
- **Cause**: Too many messages sent
- **Solution**: Wait before sending more messages (250/hour limit)

#### 4. Messages not being sent
- **Cause**: WhatsApp not enabled or credentials missing
- **Solution**: Check site settings configuration

### Debug Steps:
1. Verify all credentials in site settings
2. Test with known working phone numbers
3. Check application logs for detailed errors
4. Use Facebook's API test tools

## Security Best Practices

1. **Store tokens securely** - Use encrypted database fields
2. **Rotate tokens regularly** - Regenerate every 3-6 months
3. **Monitor usage** - Track message volumes and success rates
4. **Validate phone numbers** - Before sending messages
5. **Log all activities** - For compliance and debugging

## Support

- **Facebook Developers Documentation**: https://developers.facebook.com/docs/whatsapp/
- **Meta Business Help Center**: https://www.facebook.com/business/help
- **WhatsApp Business API Support**: Contact Meta support

---

**Note**: WhatsApp Business API access requires Meta approval and can take several weeks. Ensure your business details are complete and accurate during the application process.