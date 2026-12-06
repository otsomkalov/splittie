variable "oauth-keycloak-api-configuration-endpoint" {
  type = string
}

variable "oauth-keycloak-api-client-id" {
  type = string
}

variable "oauth-keycloak-api-client-secret" {
  type = string
}

variable "supported-image-types" {
  type = list(string)
}

variable "model-name" {
  type = string
}

variable "model-version" {
  type = string
}

variable "model-capacity" {
  type = number
}

variable "database-connection-string" {
  type = string
}

variable "web-url" {
  type = string
}

variable "keycloak-domain" {
  type = string
}

variable "keycloak-realm" {
  type = string
}

variable "keycloak-broker" {
  type = string
}

variable "env" {
  type    = string
  default = "dev"
}