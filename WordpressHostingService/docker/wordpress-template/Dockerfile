FROM wordpress:latest

# Set environment variables for WordPress
ENV WORDPRESS_DB_HOST=db
ENV WORDPRESS_DB_USER=wordpress
ENV WORDPRESS_DB_PASSWORD=wordpress_password
ENV WORDPRESS_DB_NAME=wordpress_db

# Copy custom configuration files if needed
# COPY ./wp-config.php /var/www/html/wp-config.php

# Expose the port WordPress runs on
EXPOSE 80

# Start the WordPress service
CMD ["apache2-foreground"]